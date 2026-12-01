#include "stdafx.h"

#include <stdint.h>

#include "ModLoader/ModInfo.h"

HelperFunctions helperFunctions;
char mod_path[MAX_PATH] = { 0 };

extern "C" __declspec(dllexport) void OnFrame(double delta)
{
}

extern "C" __declspec(dllexport) void __cdecl Init(const char* path, HelperFunctions& helperfunctions, uint32_t modIndex)
{
    helperFunctions = helperfunctions;
    memcpy_s(mod_path, MAX_PATH, path, strlen(path));
    helperFunctions.log_info("Initialising %%PROJECT_NAME%% mod...");
    helperFunctions.log_info("Finished setting up %%PROJECT_NAME%% mod!");
}

extern "C" __declspec(dllexport) ModInfo YHNModInfo = { ModLoaderVer };
