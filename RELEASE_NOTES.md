# DeskFlow v1.0.31

- 修复任务栏完全透明在开始菜单、搜索浮层切换后失效的问题。
- 修复关闭 DeskFlow 设置窗口到托盘后任务栏恢复不透明的问题。
- 普通 Alt-Tab/切换其他应用不再触发任务栏刷新，降低额外开销。

## 系统要求

- Windows 10（1809 及以上）/ Windows 11，64 位。
- 首次启动会释放约 40 MB 播放组件到 `%LOCALAPPDATA%\DeskFlow\runtime\vlc-3.0.21-slim2`。
- 不需要单独安装 VLC 或 .NET；使用 Windows 自带的 .NET Framework 4.8。
- 不支持 Windows 7/8.1。
