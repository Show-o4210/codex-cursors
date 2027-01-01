# Codex Pulse

[简体中文](#简体中文) · [Build from source](#build-from-source) · [Original themes](../README.md)

![Black arrow with blue breathing glow and click feedback](./docs/pulse.png)

Pulse adds a soft blue glow and left-click feedback to the Windows cursor. The glow fades into the background, shrinks with the pointer while you hold the button, then springs back on release. The animation above illustrates the effect.

| Download | What to open | What it changes |
| --- | --- | --- |
| [High refresh](https://github.com/Show-o4210/codex-cursors/raw/refs/heads/main/pulse/downloads/Codex-Pulse-High-Refresh-Windows-x64.zip) | Follow the [setup guide](./high-refresh/README.md). Windows x64 and Python 3 are required for setup. | Installs a per-user scheme with 17 roles. The tray helper animates 15 roles and preserves both busy indicators. |
| [Desktop app](https://github.com/Show-o4210/codex-cursors/raw/refs/heads/main/pulse/downloads/Codex-Pulse-Windows-x64.zip) | Extract the ZIP and launch `Codex Pulse.exe`. | Preview in the window. Click “开启桌面效果” to enable the glow. The checkbox also replaces the normal arrow temporarily. Click “停止桌面效果” before changing schemes. |
| [Offline preview](https://github.com/Show-o4210/codex-cursors/raw/refs/heads/main/pulse/downloads/Codex-Pulse-Offline.zip) | Extract the ZIP and open `index.html` in Edge or Chrome. | Adjust the glow and click response in your browser. The page leaves system settings alone. |

The downloads are free. Both Windows programs are unsigned and have a Chinese interface. Run one at a time. The offline editor can export `Pulse.ini` for the **desktop app**. Put it beside the executable and restart the app. The high-refresh helper uses its own timing.

## 简体中文

先用[离线预览](https://github.com/Show-o4210/codex-cursors/raw/refs/heads/main/pulse/downloads/Codex-Pulse-Offline.zip)感受按下、长按与回弹。完整解压后，在 Edge 或 Chrome 中打开 `index.html`，将鼠标移到预览区并按住左键。调节亮度、扩散范围和呼吸周期不会改变系统设置。

- **[高刷版](https://github.com/Show-o4210/codex-cursors/raw/refs/heads/main/pulse/downloads/Codex-Pulse-High-Refresh-Windows-x64.zip)** 适合日常使用。包内已有全部资源，首次注册方案需要 Python 3。请先阅读[安装、退出与恢复说明](./high-refresh/README.md#简体中文)。Windows 绘制指针，透明窗口单独绘制蓝光。
- **[独立桌面版](https://github.com/Show-o4210/codex-cursors/raw/refs/heads/main/pulse/downloads/Codex-Pulse-Windows-x64.zip)** 无需安装。双击 `Codex Pulse.exe` 先在窗口内试用，再点“开启桌面效果”。勾选替换选项可暂时使用黑色箭头。将离线预览导出的 `Pulse.ini` 放在程序旁，重启程序后生效。[详细说明](./desktop/使用说明.txt)

两个程序均未签名，请分别运行。切换鼠标方案前先退出程序。如果进程意外结束后指针没有恢复，按 Win + R 运行 `main.cpl`，在“指针”选项卡重新应用原方案。

## Build from source

From the repository root on Windows x64, use PowerShell 7, Node.js 24, Python 3.14 and the .NET Framework 4.x C# compiler. These commands build and validate the downloads without installing a cursor scheme.

```powershell
node ./pulse/build.mjs
./pulse/desktop/build.ps1
node ./pulse/high-refresh/prepare.mjs
./pulse/high-refresh/build.ps1
python ./pulse/high-refresh/verify.py
python ./pulse/high-refresh/package.py
```

The ZIP files land in `pulse/dist`. The generator reads the included `Windows/10-11/Computer Use Dark` directory. No additional packages or external artwork downloads are required.

## Credits

[Codex Cursors by silencen0va](https://github.com/silencen0va/codex-cursors) provides the artwork for 16 roles. Pulse generates the normal arrow from geometry, draws the glow separately in the high-refresh edition and implements the click animation. The original materials and modifications to them are subject to the [Codex Cursors License](../LICENSE). Keep the attribution and distribute those materials free of charge.

Pulse is an unofficial experiment maintained in this fork by [Show-o4210](https://github.com/Show-o4210).
