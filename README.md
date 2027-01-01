# Codex Pulse

**简体中文** · [English](./README.en.md) · [Русский](./README.ru.md)

**仅支持 Windows 10 / 11 x64。** Pulse 把 Codex Computer Use 风格的黑色箭头和蓝色柔光带到桌面。待机时光晕缓缓呼吸，按住左键时和指针一起缩小，松手后轻轻回弹。

![高刷版动效演示。左侧指针移动、单击和长按，右侧同步显示鼠标左键状态、指针缩放比例和最近三秒的变化曲线。](./pulse/docs/pulse.gif)

高刷版每 **2.8 秒**呼吸一次。按下约 **86 毫秒**后，指针缩到原来的 **94.2%**，松手后约 **300 毫秒**回稳。GIF 按程序参数放大渲染，右侧曲线记录最近三秒的指针大小。

## 下载

| 版本 | 用途 | 使用方式 |
| --- | --- | --- |
| **[高刷版](https://github.com/Show-o4210/codex-cursors/raw/refs/heads/main/pulse/downloads/Codex-Pulse-High-Refresh-Windows-x64.zip)** | 日常使用整套 17 种系统指针 | 首次安装需要 Python 3，详见[下方步骤](#安装高刷版) |
| [独立桌面版](https://github.com/Show-o4210/codex-cursors/raw/refs/heads/main/pulse/downloads/Codex-Pulse-Windows-x64.zip) | 临时启用柔光，或调节亮度、扩散范围和呼吸节奏 | 解压后打开 `Codex Pulse.exe`，点击“开启桌面效果” |
| [离线预览](https://github.com/Show-o4210/codex-cursors/raw/refs/heads/main/pulse/downloads/Codex-Pulse-Offline.zip) | 先在浏览器里试手感，保持系统指针不变 | 完整解压，用 Edge 或 Chrome 打开 `index.html` |

高刷版由 Windows 绘制指针，另用可穿透点击的透明窗口绘制光晕。15 种指针响应左键，另外两种保留“忙”和“后台运行”的转圈动画。离线预览导出的 `Pulse.ini` 只用于独立桌面版。

## 安装高刷版

两个桌面程序均未签名，请勿同时运行。**如果已经启用了 Codex Pulse Native 方案**，先退出旧助手，再双击 `Soft\PulseSoft.exe` 即可。

首次安装时，请先选用一个有名称、17 项指针文件齐全的 Windows 方案。完整解压高刷包，保留解压目录，在该目录打开 PowerShell。逐条执行以下命令，遇到错误请停止。

```powershell
python ./verify.py
python ./scheme.py backup
python ./scheme.py install
Start-Process -FilePath './Soft/PulseSoft.exe' -WindowStyle Hidden
```

第二步会将原方案保存到本机的 `previous.json`，请保留这份备份。第三步会切换当前用户的系统指针。

- **暂停或退出**　右键托盘图标可暂停回弹或退出助手。退出后仍使用 Pulse 原生方案。
- **恢复原指针**　退出助手后，在备份所在目录运行 `python ./scheme.py restore`，也可以运行 `main.cpl` 手动切换方案。

[高刷版设置与登录启动](./pulse/high-refresh/README.md#简体中文) · [独立桌面版使用说明](./pulse/desktop/使用说明.txt) · [从源码构建](./pulse/README.md#build-from-source)

## 来源与许可

Pulse 是由 [Show-o4210](https://github.com/Show-o4210) 维护的非官方项目。常规箭头由几何模型生成，另外 16 种指针改自 [Codex Cursors by silencen0va](https://github.com/silencen0va/codex-cursors)。分发原项目素材及其修改版时，请保留署名并免费提供，详见[许可证](./LICENSE)。

需要原版浅色、深色主题或 macOS、Linux 指针，请查看[上游主题与安装指南](./README.zh-CN.md)。
