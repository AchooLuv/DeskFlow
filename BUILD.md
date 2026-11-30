# 构建 DeskFlow

构建产物是单文件 `DeskFlow.exe`，VLC 运行库会被压缩后嵌入可执行文件。

## 需要

- Windows 10/11 x64
- .NET Framework 4.8（Windows 自带）
- Roslyn C# 编译器（例如 NuGet 包 `Microsoft.Net.Compilers` 3.11，解压到 `.cache\roslyn`）
- VLC 3.0.21 win64 便携包，解压到 `.cache\vlc\vlc-3.0.21`
- 官方 libwebp 1.6.0 Windows x64 包中的 `dwebp.exe`，放到 `assets\tools\dwebp.exe`

## 构建

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File build.ps1
```

输出：

- `build\DeskFlow.exe`：单文件可执行程序
- `build\DeskFlow-1.0.31-win64.zip`：含程序、README 与许可文件的便携包

## 精简构建

如果只需要本地视频播放，可以构建精简版；它会按 `assets\runtime-plugins-slim.txt` 只打包必要的 VLC 插件，去掉 VLC GUI、编码器、串流、可视化和网络访问插件：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File build-slim.ps1
```

输出：

- `build\DeskFlow-slim.exe`：约 19 MB
- `build\DeskFlow-1.0.31-slim-win64.zip`：约 19 MB 的便携包
- 首次启动释放的 runtime 约 40 MB

已测试的格式包括 MKV、MP4、AVI、MOV、WMV、WEBM，以及 H.264、HEVC、AV1、VP8、VP9、MPEG-2 编码。完整版 `build.ps1` 保留作为兼容性兜底。
