# Codex Pulse · 高刷版

[中文首页](../../README.md) · [English](#first-setup)

**仅支持 Windows 10 / 11 x64** · 首次安装需要 Python 3

## 简体中文

完整解压到方便长期保留的位置。包内含已编译的托盘助手和 49 个资源文件，不用另外下载指针或安装 Node.js。程序未签名。请先退出其他指针助手。

1. **已有 Codex Pulse Native 方案**时，直接启动 `Soft\PulseSoft.exe`。保持 `Core`、`Frames` 和程序在同一目录。
2. **首次安装**时，请先在 Windows 中选用一个有名称、17 项指针文件齐全的方案。在解压目录打开 PowerShell，依次运行下方四条命令，遇到错误请停止。第一条只检查文件，第二条将当前设置备份到 `previous.json`，第三条把方案复制到 `%LOCALAPPDATA%\CodexPulse\Native` 并切换当前用户的指针，第四条启动助手。

   ```powershell
   python ./verify.py
   python ./scheme.py backup
   python ./scheme.py install
   Start-Process -FilePath './Soft/PulseSoft.exe' -WindowStyle Hidden
   ```

3. **日常使用**时，右键托盘图标可暂停回弹或退出。退出后回到原生动画，光晕边缘可能再次显现。程序读取当前指针位置和左键状态，不记录点击。应用隐藏或自行绘制指针时，柔光可能不显示。
4. **按需随登录启动**时，可在 `shell:startup` 添加指向 `Soft\PulseSoft.exe` 的快捷方式，参数为 `--login`。程序不会自行添加启动项。
5. **恢复之前的方案**时，先退出助手并移出自行添加的启动快捷方式，再回到保留了备份的目录运行 `python ./scheme.py restore`。恢复操作会保留 Pulse 文件和已注册的方案。也可运行 `main.cpl` 手动切换。

## First setup

**Windows 10 and 11 x64 only.** Python 3 is required for the first setup.

Extract the entire ZIP to a folder you plan to keep. All 49 resources are included. The tray helper is unsigned. Close any other cursor helper before continuing. The installer expects an existing, named Windows scheme with files for all 17 roles. It stops if that scheme cannot be backed up or if a Pulse scheme or installation already exists.

If you already use Codex Pulse Native, exit any previous helper and open `Soft\PulseSoft.exe` directly. For a new setup, run each command in PowerShell from the extracted directory. Stop on the first error.

```powershell
python ./verify.py
python ./scheme.py backup
python ./scheme.py install
Start-Process -FilePath './Soft/PulseSoft.exe' -WindowStyle Hidden
```

The first command checks the files without changing the desktop. Keep the local `previous.json` created by the backup. Installation copies the scheme to `%LOCALAPPDATA%\CodexPulse\Native` and switches the current user's pointers. Keep the executable with its `Core` and `Frames` folders. It reads the cursor position and left button state without recording input. Custom and hidden pointers may not show the glow.

Right-click the tray icon to pause the click effect or exit. Exiting restores the native images. To switch back to the previous scheme, exit Pulse, remove any login shortcut you created, then run `python ./scheme.py restore` in the directory containing the backup. This keeps the Pulse files and registered scheme. You can also select another scheme in `main.cpl`.

## Motion and verification

Windows handles the cursor and its hotspot. A separate click-through layer draws the soft blue light over a 2.8-second cycle. Pressing shrinks the pointer to 94.2% in about 86 ms. Releasing settles it in about 300 ms. The helper selects among 71 precomputed sizes using elapsed time. The busy and working indicators keep their original animations.

Tested on Windows x64 at 150% scaling and 200 Hz. The animation loop targeted 5 ms per update. Actual display timing varies. The included `verify.py` checks 1,140 layered frames, 17 hotspots and 15 neutral poses using Windows off-screen drawing.

## Credits

**Codex Cursors by silencen0va** · [Upstream project](https://github.com/silencen0va/codex-cursors). Pulse adapts 16 cursor roles, generates the arrow from geometry and adds a breathing glow and click response. See the [original license](../../LICENSE), also included as `LICENSE.txt` in the free ZIP.
