using System.Reflection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Ws;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Servers;

namespace SPTCurrencyEditor;

/// <summary>
///     Reads and writes the account TarCoin (TC) balance shown in the Expansion Hub store
/// </summary>
[Injectable(InjectionType.Singleton)]
public class TarcoinBalanceEditor(
    ISptLogger<TarcoinBalanceEditor> logger,
    SaveServer saveServer,
    NotificationSendHelper notificationSendHelper,
    ModHelper modHelper
)
{
    private CurrencyEditorConfig? _config;

    public CurrencyEditorConfig Config => _config ??= LoadConfig();

    public bool HasProfile(MongoId sessionId)
    {
        return saveServer.GetProfile(sessionId)?.CharacterData?.PmcData is not null;
    }

    public int? GetBalance(MongoId sessionId)
    {
        var pmc = saveServer.GetProfile(sessionId)?.CharacterData?.PmcData;
        return pmc is null ? null : pmc.TarCoinBalance.GetValueOrDefault();
    }

    /// <summary>
    ///     Set the balance, clamped to 0..int.MaxValue, push it to the game client and save the profile
    /// </summary>
    /// <returns>New balance, or null if the profile has no PMC data</returns>
    public async Task<int?> SetBalanceAsync(MongoId sessionId, long amount, bool notifyClient = true)
    {
        var pmc = saveServer.GetProfile(sessionId)?.CharacterData?.PmcData;
        if (pmc is null)
        {
            return null;
        }

        var newBalance = (int)Math.Clamp(amount, 0, int.MaxValue);
        pmc.TarCoinBalance = newBalance;

        if (notifyClient)
        {
            await NotifyClientAsync(sessionId, newBalance);
        }

        await saveServer.SaveProfileAsync(sessionId);
        return newBalance;
    }

    public async Task<int?> AddBalanceAsync(MongoId sessionId, long delta, bool notifyClient = true)
    {
        var current = GetBalance(sessionId);
        if (current is null)
        {
            return null;
        }

        return await SetBalanceAsync(sessionId, current.Value + delta, notifyClient);
    }

    private async Task NotifyClientAsync(MongoId sessionId, int balance)
    {
        try
        {
            // Same event the server sends after a store purchase, updates the TC counter without a restart
            await notificationSendHelper.SendMessageAsync(
                sessionId,
                new WsExpansionsBalance
                {
                    EventType = NotificationEventType.UpdateAccountTarcoinBalance,
                    EventIdentifier = new MongoId(),
                    Balance = balance,
                }
            );
        }
        catch (Exception ex)
        {
            logger.Debug($"[SPT Currency Editor] Unable to notify client {sessionId} of new TC balance: {ex.Message}");
        }
    }

    private CurrencyEditorConfig LoadConfig()
    {
        var modFolder = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
        var configFolder = Path.Combine(modFolder, "config");

        try
        {
            if (File.Exists(Path.Combine(configFolder, "config.json")))
            {
                return modHelper.GetJsonDataFromFile<CurrencyEditorConfig>(configFolder, "config.json") ?? new CurrencyEditorConfig();
            }

            logger.Warning($"[SPT Currency Editor] No config found at {configFolder}, using defaults");
        }
        catch (Exception ex)
        {
            logger.Error($"[SPT Currency Editor] Failed to read config.json, using defaults: {ex.Message}");
        }

        return new CurrencyEditorConfig();
    }
}
