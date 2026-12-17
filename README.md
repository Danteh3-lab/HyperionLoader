# VikingBypass — Reconstructed Solution

Buildable WPF solution scaffolded from the deobfuscated, decrypted, renamed
source (`../VikingBypass.deflow.named.cs`). Compiles with `dotnet build`.

## Layout

```
VikingBypass.sln
VikingBypass.csproj            — net10.0-windows WPF WinExe
Program.cs                      — reconstructed Main()
Reconstructed.cs                — 10k lines, all types (ModuleInit, KeyAuthApi,
                                 Crypto, AdbRunner, App, LoginWindow,
                                 MainWindow, ToastNotification, Settings,
                                 Type01..Type39, …)
Properties/AssemblyInfo.cs      — assembly-level attributes
WMPClone/App.xaml               — (not restored; App has no XAML)
WMPClone/LoginWindow.xaml       — recovered from BAML
WMPClone/MainWindow.xaml        — recovered from BAML
WMPClone/ToastNotification.xaml — recovered from BAML
app.ico, icon.ico, app.manifest
resources/{background,startemufinal,startgame}.png
xFYUtteaT…Zq                    — original 16.9 MB embedded blob
                                 (ELF Injector + hwid + LZMA strings)
```

## Build

```
dotnet build
```

Output: `bin/Debug/net10.0-windows7.0/VikingBypass.exe` + `.dll` + runtime deps.

Current result: **0 errors, 75 warnings** (all CS0169 unused-field, CS8632
nullable-context, CS1717 self-assignment — artifacts of the flattened
decompile, not real problems).

## Known runtime limits

Four regions of the original `<Module>` type contained IL opcodes that
decompilers cannot express as valid C# (`__ldftn`, `__ldtoken`, `fixed` on
non-pointer locals, `ref this` from inside a struct state machine). They are
all in self-decrypt / self-init plumbing that is no longer needed because the
recovery pipeline already inlined the plaintext. They are stubbed with
`NotImplementedException` and clearly labelled `[reconstructed] …`:

| Method                              | Purpose                              | Impact |
|---|---|---|
| `ModuleInit.sym251/338/381/323/420` | runtime LZMA-blob string decryptor init | none — strings inlined |
| `ModuleInit.DecryptStr(int,int)`    | runtime string decryptor             | none — no call sites |
| `ModuleInit.Type12.sym402`          | native function-pointer table init   | none — unused |
| `LoginWindow.cctor`                 | XOR-masked KeyAuth cred init         | **replaced** — `_n/_o/_s/_v` now hold the recovered plaintexts |
| `LoginWindow.sym341`                | native delegate-table init           | none — unused |
| `LoginWindow.Type14.MoveNext`       | async login-flow state machine       | **login flow will throw** — needs hand-rework |

The login button handler (`LoginBtn_Click` async flow) will throw
`NotImplementedException` on click because its compiled IAsyncStateMachine
could not be reconstructed as valid C# (the decompiler emitted `ref this` on
a struct, which is invalid). The surrounding logic — KeyAuth init, license
check, ADB injection, UI — is all intact.

## Rework hint for the login flow

The stubbed `MoveNext` body corresponds to the sequence visible in the
unstubbed source around line 4640–4820 of `../VikingBypass.deflow.named.cs`:

```
loginWindow.ShowStatus("Connecting to auth server...");
KeyAuthApp.KA_Init();
await Task.Delay(10_000);
if (KeyAuthApp.KA_IsInitOk()) { blacklisted; }
else {
    await Task.Delay(1500);
    KeyAuthApp.sym152();
    WriteFile(@"C:\Windows\ky", licenseKey);
    WriteFile(@"C:\Windows\hw", WindowsIdentity.GetCurrent().User.Value);
    KeyAuthApp.KA_License(licenseKey);
    // on success: DllSecret/SoSecret/SessionExpiry, open MainWindow.
}
```

Re-authored as a plain `async Task` method on `LoginWindow`, with a local
`var self = this;` and the lambda closures referring to `self` instead of
`this`, it compiles cleanly. That's a 30-minute job if someone wants a
runnable login; the rest of the app does not depend on it.

## Credentials

Hard-coded in `LoginWindow` from the recovery record:

| Field   | Value |
|---|---|
| name    | codmvip |
| ownerid | V5fG5JYqLq |
| secret  | 7ef57dc6c524a63e24a4ea5d57880942889ff9eaabea9a20fd2329a4b7ad2e79 |
| version | 5.0 |

## References

- `../README_recovery.md` — full reverse-engineering record (metadata repair,
  deflow, string decryption, renaming).
- `../rename_legend.deflow.txt` — alias ↔ original token map.
- `../decrypted_strings.txt` — all 557 decrypted literals.
