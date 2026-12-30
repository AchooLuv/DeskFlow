# VidFlow — Windows 10/11 动态壁纸引擎 / Live Wallpaper Engine

VidFlow 是一个**免费、开源、轻量的 Windows 10/11 动态壁纸引擎**。它可以把图片文件夹变成自动轮播的桌面壁纸，也可以把 MKV、MP4、AVI 等视频直接放到桌面，并让任务栏保持完全透明。

![VidFlow 动态壁纸引擎主界面](docs/screenshot.jpg)

## 核心功能

### 图片轮播壁纸

- 支持 **WEBP、JPG/JPEG、PNG、BMP、GIF**（静态首帧）
- 轮播间隔可设置 **3 秒 – 1 小时**
- 支持随机顺序
- 直接选择图片文件夹作为轮播源，自动识别图片并支持刷新列表
- 图片按“填满屏幕”方式缩放，保留原始比例并居中裁切
- 自动纠正 JPEG EXIF 方向
- 系统没有 WebP 解码器时，使用内置 `dwebp` 解码
- 默认点击左侧页面只打开设置，不立即切换壁纸；点击“应用为壁纸”后生效

### 视频动态壁纸

![VidFlow 视频动态壁纸](docs/screenshot-video.jpg)

- 支持 **MKV、MP4、AVI、MOV、WMV、WEBM、FLV、M4V、TS、MPG** 等常见格式
- 播放倍率 **0.25× – 2.00×**
- 音量 **0 – 100%**，默认静音
- 循环播放默认开启，可关闭
- 使用 VLC 3.0.21 播放引擎，优先硬件解码
- 视频嵌入桌面 WorkerW，位于桌面图标下方
- 选择视频后自动抓取并显示视频封面

### 桌面与系统集成

![VidFlow 设置界面](docs/screenshot-settings.jpg)

- **任务栏完全透明**，不使用毛玻璃 / 亚克力效果
- 开始菜单、搜索浮层、VidFlow 自身窗口切换后会自动恢复透明
- 全屏游戏或全屏视频运行时自动暂停壁纸
- 使用电池时可自动暂停，延长续航
- 锁屏时暂停，解锁后恢复
- 关闭窗口默认最小化到托盘
- 托盘菜单可暂停、下一张、切换任务栏透明或退出
- 可选开机自动启动
- 单实例运行；重复启动会唤醒已经运行的 VidFlow

## 下载与安装

从 [GitHub Releases](https://github.com/AchooLuv/DeskFlow/releases) 下载并运行对应版本的 **`VidFlow-v<版本号>-Setup.exe`**。

- 默认安装到 `%LOCALAPPDATA%\Programs\VidFlow`，无需管理员权限。开始菜单会添加快捷方式，桌面快捷方式可选。
- 安装包内含 VLC 和 WebP 解码组件，支持离线安装。首次启动无需再解压播放组件。
- VidFlow 使用 `%APPDATA%\VidFlow` 保存设置，不导入 DeskFlow 的旧设置。
- 可在 Windows 的应用设置中卸载 VidFlow。卸载会移除程序、播放组件、快捷方式和 VidFlow 的开机启动项，保留用户设置。

程序未购买代码签名证书，Windows SmartScreen 可能提示“未知发布者”。

## 系统要求

- **Windows 10（1809 及以上）/ Windows 11，64 位**
- 需要 .NET Framework 4.8 或更高版本。安装程序会检查是否满足要求。
- 不需要单独安装 VLC；播放引擎已内置

开发构建见 [docs/BUILD.md](docs/BUILD.md)。

## 已知限制

- 当前版本只把壁纸铺在主显示器上；多显示器扩展桌面暂未支持
- 图片轮播不递归扫描子文件夹
- Windows 11 22H2（22621.1343）之后，微软限制了第三方程序修改任务栏背景；VidFlow 会尝试，若系统接管则保持默认外观
- 任务栏透明属于未公开 API 的兼容实现，在部分自定义主题或第三方任务栏工具共存时可能失效
- 未购买代码签名证书，SmartScreen 可能提示“未知发布者”

## English

VidFlow is a **free, open-source live wallpaper engine for Windows 10/11**. It supports **image slideshow wallpapers** (WEBP, JPG, PNG, BMP, GIF) and **video wallpapers** (MKV, MP4, AVI, MOV, WMV, WEBM) with playback speed, volume, looping, hardware-accelerated decoding, a fully transparent taskbar, and automatic pause when a fullscreen app, lock screen, or battery mode is active.

It is a lightweight, simple alternative to Wallpaper Engine and Lively Wallpaper for users who only need local image or video desktop wallpapers, without a workshop, web wallpapers, or a plugin ecosystem.

## 许可

VidFlow 以 **GNU GPL v3** 发布。它动态加载 VLC 3.0.21（GPLv2+），并使用 libwebp 的 `dwebp`（BSD-3-Clause）。完整许可见 [LICENSE](LICENSE) 与 [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt)，程序“设置 → 开源许可”中也可查看。
