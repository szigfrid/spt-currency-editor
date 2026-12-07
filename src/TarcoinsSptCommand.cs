using System.Globalization;
using System.Text.RegularExpressions;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers.Dialogue.Commando.SptCommands;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Dialog;
using SPTarkov.Server.Core.Models.Eft.Profile;
using SPTarkov.Server.Core.Services.Commerce;

namespace SPTCurrencyEditor;

/// <summary>
///     In-game chat command, send it to the "Commando" friend: spt tarcoins [balance|set|add|remove] [amount]
/// </summary>
[Injectable]
public partial class TarcoinsSptCommand(TarcoinBalanceEditor editor, MailSendService mailSendService) : ISptCommand
{
    [GeneratedRegex(@"^spt\s+tarcoins(?:\s+(balance|set|add|remove)(?:\s+([0-9][0-9_,\s]*))?)?\s*$", RegexOptions.IgnoreCase)]
    private static partial Regex CommandRegex();

    public string Command => "tarcoins";

    public string CommandHelp =>
        "spt tarcoins\n"
        + "============\n"
        + "Changes your TarCoin (TC) balance shown in the Expansion Hub store.\n\n"
        + "\tspt tarcoins balance\n\t\tShows your current balance\n\n"
        + "\tspt tarcoins set [amount]\n\t\tEx: spt tarcoins set 50000\n\n"
        + "\tspt tarcoins add [amount]\n\t\tEx: spt tarcoins add 12000\n\n"
        + "\tspt tarcoins remove [amount]\n\t\tEx: spt tarcoins remove 3000";

    public async ValueTask<string> PerformAction(UserDialogInfo commandHandler, MongoId sessionId, SendMessageRequest request)
    {
        if (!editor.Config.Enabled || !editor.Config.ChatCommandEnabled)
        {
            Reply(sessionId, commandHandler, "The tarcoins command is disabled in SPT Currency Editor's config.json.");
            return request.DialogId;
        }

        var match = CommandRegex().Match(request.Text?.Trim() ?? string.Empty);
        if (!match.Success)
        {
            Reply(sessionId, commandHandler, "Invalid use of tarcoins command.\n\n" + CommandHelp);
            return request.DialogId;
        }

        var action = match.Groups[1].Success ? match.Groups[1].Value.ToLowerInvariant() : "balance";
        var current = editor.GetBalance(sessionId);
        if (current is null)
        {
            Reply(sessionId, commandHandler, "Unable to find your PMC profile.");
            return request.DialogId;
        }

        if (action == "balance")
        {
            Reply(sessionId, commandHandler, $"Your TarCoin balance is {Format(current.Value)} TC.");
            return request.DialogId;
        }

        if (!TryParseAmount(match.Groups[2].Value, out var amount))
        {
            Reply(sessionId, commandHandler, $"Missing or invalid amount. Ex: spt tarcoins {action} 50000 (max {Format(int.MaxValue)})");
            return request.DialogId;
        }

        var updated = action switch
        {
            "set" => await editor.SetBalanceAsync(sessionId, amount),
            "add" => await editor.AddBalanceAsync(sessionId, amount),
            _ => await editor.AddBalanceAsync(sessionId, -amount),
        };

        Reply(sessionId, commandHandler, $"TarCoin balance changed: {Format(current.Value)} TC -> {Format(updated ?? 0)} TC.");
        return request.DialogId;
    }

    private static bool TryParseAmount(string raw, out long amount)
    {
        var digits = new string(raw.Where(char.IsDigit).ToArray());
        amount = 0;
        return digits.Length is > 0 and <= 10
            && long.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out amount)
            && amount <= int.MaxValue;
    }

    private static string Format(long value)
    {
        return value.ToString("N0", CultureInfo.InvariantCulture).Replace(",", " ");
    }

    private void Reply(MongoId sessionId, UserDialogInfo commandHandler, string message)
    {
        mailSendService.SendUserMessageToPlayer(sessionId, commandHandler, message, null, 172800L);
    }
}
