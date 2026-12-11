@echo off
rem Builds, tests and packs Common.Logging. Arguments are passed to build.ps1, e.g. build.cmd -SkipTests
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build.ps1" %*
exit /b %ERRORLEVEL%
