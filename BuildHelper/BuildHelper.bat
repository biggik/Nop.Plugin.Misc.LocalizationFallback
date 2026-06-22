@echo off
set plugin=Misc.LocalizationFallback
if "%~1" == "" goto MissingParam
if "%~2" == "" goto MissingParam
set nopVersion=%1
set configuration=%2
echo Running custom build step for %plugin% (%configuration%) and %nopVersion%

echo %cd%
del ..\_build\%configuration%\nop.core.* /q > nul
del ..\_build\%configuration%\nop.data.* /q > nul
del ..\_build\%configuration%\nop.web.* /q > nul
del ..\_build\%configuration%\nop.services.* /q > nul
rd ..\_build\%configuration%\ref /s /q > nul
rd ..\_build\%configuration%\refs /s /q > nul
rd ..\_build\%configuration%\runtimes /s /q > nul

if "%configuration%" == "release" goto AllDone

set nopOut="n:\nopCommerce %nopVersion%\Presentation\Nop.Web\Plugins\%plugin%"
if not exist %nopOut% (
    mkdir %nopOut%
    echo Created %nopOut%
)
if not exist %nopOut%\Views (
    mkdir %nopOut%\Views
    echo Created %nopOut%\Views
)
xcopy /d /y /Q "..\_build\%configuration%\logo.jpg" %nopOut%\. > nul
xcopy /d /y /Q "..\_build\%configuration%\plugin.json" %nopOut%\. > nul
xcopy /d /y /Q "..\_build\%configuration%\Nop.Plugin.%plugin%*.*" %nopOut%\. > nul
xcopy /d /y /Q "..\_build\%configuration%\nopLocalizationHelper.dll" %nopOut%\. > nul
xcopy /d /y /Q /S "..\_build\%configuration%\Views\." %nopOut%\Views\. > nul
echo %nopOut% was updated
goto AllDone
:MissingParam
echo This command script requires two parameters - the nopCommerce version and build configuration
:AllDone
