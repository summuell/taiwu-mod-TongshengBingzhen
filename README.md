# 铜生丙阵调整

太吾绘卷 Mod：调整铜生的丙阵指令效果。

## 功能

- **永久持续**：丙阵效果整场战斗永不消失
- **冷却为零**：使用后立即可再次使用
- **自动触发**：进入战斗自动释放丙阵，无需手动操作

## 安装

将 `mod/` 下的 `Config.Lua` 和 `Plugins/` 复制到 `<游戏目录>/Mod/铜生丙阵调整/`，然后在游戏 Mod 管理器中勾选即可。

## 编译

需 .NET 8+ SDK：

```powershell
dotnet build src/TongshengBingZhenAdjust.Backend/TongshengBingZhenAdjust.Backend.csproj -c Release
```

产物输出到 `mod/Plugins/TongshengBingZhenAdjust.Backend.dll`。
