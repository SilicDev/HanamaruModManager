sleep(10)
echo f | xcopy .\temp . /Y
DEL /Q .\temp
rmdir .\temp
DEL /Q update.bat
HanamaruModManager.exe