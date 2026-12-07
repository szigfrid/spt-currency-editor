using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Servers;

namespace SPTCurrencyEditor;

/// <summary>
///     Applies the configured TarCoin balance once profiles have been loaded (after SaveCallbacks)
/// </summary>
[Injectable(TypePriority = OnLoadOrder.PostLoad + 1)]
public class ApplyBalanceOnStartup(
    ISptLogger<ApplyBalanceOnStartup> logger,
    SaveServer saveServer,
    TarcoinBalanceEditor editor
) : IOnLoad
{
    public async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var config = editor.Config;
        if (!config.Enabled)
        {
            logger.Info("[SPT Currency Editor] Disabled in config");
            return;
        }

        if (!config.ApplyOnServerStart)
        {
            logger.Info("[SPT Currency Editor] Loaded, startup balance edit is off (chat command still available)");
            return;
        }

        var isAdd = string.Equals(config.Mode, "add", StringComparison.OrdinalIgnoreCase);
        if (!isAdd && !string.Equals(config.Mode, "set", StringComparison.OrdinalIgnoreCase))
        {
            logger.Error($"[SPT Currency Editor] Unknown mode '{config.Mode}', expected 'set' or 'add'. Nothing changed");
            return;
        }

        var filter = config.ProfileIds.Where(id => !string.IsNullOrWhiteSpace(id)).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var (profileId, profile) in saveServer.GetProfiles())
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (filter.Count > 0 && !filter.Contains(profileId.ToString()))
            {
                continue;
            }

            // Profiles that haven't finished character creation have no PMC info yet
            if (profile.CharacterData?.PmcData?.Info is null)
            {
                continue;
            }

            var before = editor.GetBalance(profileId) ?? 0;
            var after = isAdd
                ? await editor.AddBalanceAsync(profileId, config.Amount, notifyClient: false)
                : await editor.SetBalanceAsync(profileId, config.Amount, notifyClient: false);

            var name = profile.CharacterData.PmcData.Info.Nickname ?? profile.ProfileInfo?.Username ?? profileId.ToString();
            logger.Success($"[SPT Currency Editor] {name} ({profileId}): TarCoins {before:N0} -> {after:N0}");
        }
    }
}
