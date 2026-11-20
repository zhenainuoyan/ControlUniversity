@echo off
chcp 65001 >nul
title ControlUniversity - GitHub 自动同步服务
cd /d "%~dp0"

echo ================================================================
echo   ControlUniversity - GitHub 全自动提交推送服务
echo ================================================================
echo [说明] 本服务每 10 秒自动检测一次代码变动。
echo [提示] 只要你在 Visual Studio 中保存代码，它就会自动 commit 并 push 到 GitHub。
echo [停止] 无需使用时，直接关闭本黑色命令行窗口即可。
echo ================================================================
echo.

:loop
timeout /t 10 /nobreak >nul
for /f %%i in ('git status --porcelain 2^>nul') do (
    goto sync
)
goto loop

:sync
echo [%date% %time%] 检测到代码更新，正在自动提交并推送到 GitHub...
git add -A
git commit -m "auto: 自动同步代码更新 (%date% %time%)"
git push origin main
echo [%date% %time%] >>> 同步成功！继续监听中...
echo.
goto loop
