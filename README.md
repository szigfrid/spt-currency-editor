# SPT Currency Editor

An unofficial, offline-only server mod for **SPT 5.0**. Set or adjust your **TarCoin (TC)** balance, the currency shown in the top-right corner of the Expansion Hub store.

The mod edits profiles on your own local SPT server. It is not for online play and does not connect to or modify any online service.

## Features

- Set a balance or add/subtract TC when the server starts.
- Optionally limit startup edits to selected profile IDs.
- Change your balance in game through the Commando chat bot.
- Save changes to the profile and send the game a balance update.

## Compatibility

- **SPT:** 5.0.x
- **.NET:** 10.0 runtime for the server; .NET 10 SDK to build from source.

SPT beta builds can change. If a later SPT version rejects the mod, check compatibility before using it.

## Install

1. Back up your SPT profile before installing or changing your balance.
2. Build the mod, or use the ready-to-copy folder under `dist\SPT\SPT_Runtime\user\mods\`.
3. Copy the `SPTCurrencyEditor` folder into your SPT server's `user\mods\` folder. For example:

   ```text
   <SPT install>\SPT_Runtime\user\mods\SPTCurrencyEditor\
   ```

   The folder should contain `SPTCurrencyEditor.dll` and `config\config.json`.
4. Start the SPT server. On startup, the console should log the profile and the balance change, for example:

   ```text
   [SPT Currency Editor] karl (...): TarCoins 0 -> 100,000
   ```

5. Start the game and check the TC counter in the Expansion Hub store.

If you build with `-p:DeployToSpt=true`, the project copies the mod to the SPT install configured by `SptServerPath`. It leaves an existing config file unchanged.

## Configuration

Edit `user\mods\SPTCurrencyEditor\config\config.json`:

```json
{
    "enabled": true,
    "applyOnServerStart": true,
    "mode": "set",
    "amount": 100000,
    "profileIds": [],
    "chatCommandEnabled": true
}
```

| Setting | Default | Description |
| --- | --- | --- |
| `enabled` | `true` | Enables or disables the whole mod. |
| `applyOnServerStart` | `true` | Applies `mode` and `amount` to profiles whenever the server starts. |
| `mode` | `"set"` | `"set"` replaces the balance; `"add"` adds `amount` to the current balance. |
| `amount` | `100000` | Amount of TC. In `"add"` mode, a negative value subtracts TC. The result is clamped to `0` through `2,147,483,647`. |
| `profileIds` | `[]` | Profile IDs to edit at startup. An empty list means all profiles. |
| `chatCommandEnabled` | `true` | Enables or disables the in-game chat command. |

**Note:** Startup changes happen on every server start. With `"mode": "set"`, the balance is reset to `amount` each time. With `"mode": "add"`, that amount is applied again each time, so it accumulates. To make changes only through chat, set `"applyOnServerStart": false`.

Example: give one profile exactly 250,000 TC on startup:

```json
{
    "enabled": true,
    "applyOnServerStart": true,
    "mode": "set",
    "amount": 250000,
    "profileIds": ["YOUR_PROFILE_ID"],
    "chatCommandEnabled": true
}
```

## In-game commands

Open **Messenger**, select the **Commando** friend, and send:

| Command | Effect |
| --- | --- |
| `spt tarcoins` | Shows your current balance. |
| `spt tarcoins balance` | Shows your current balance. |
| `spt tarcoins set 50000` | Sets your balance to 50,000 TC. |
| `spt tarcoins add 12000` | Adds 12,000 TC. |
| `spt tarcoins remove 3000` | Removes 3,000 TC. |

Use whole numbers; commas, underscores, and spaces in the amount are accepted. The chat command changes only the profile of the player who sent it. If the client does not show the new counter immediately, return to the menu or reconnect to your local server.

## Build from source

Install the .NET 10 SDK. By default, the project references SPT assemblies in `C:\SPT\SPT_Runtime`. From the project directory, run:

```powershell
dotnet build -c Release
```

The packaged mod is created at:

```text
dist\SPT\SPT_Runtime\user\mods\SPTCurrencyEditor\
```

To deploy directly to an SPT install:

```powershell
dotnet build -c Release -p:DeployToSpt=true
```

To use a different SPT server directory:

```powershell
dotnet build -c Release -p:SptServerPath="D:\SPT\SPT_Runtime"
```

## Troubleshooting

- **Mod does not appear to load:** Check the server console for a mod-loading error. Confirm the DLL is directly inside `user\mods\SPTCurrencyEditor\` and that the server is running SPT 5.0.x.
- **Startup amount is applied again:** This is expected when `applyOnServerStart` is `true`. Set it to `false` if you only want to use chat commands.
- **Chat command is unavailable:** Confirm `enabled` and `chatCommandEnabled` are `true`, and send the command to the Commando friend.
- **Balance changed but is not visible in game:** Return to the menu or reconnect to your local server.

## License

The project metadata declares the MIT license. Include a `LICENSE` file in the repository when publishing it under MIT.
