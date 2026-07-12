using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using PluginConfig.API;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace WarriorOfThePeople; 
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.eternalUnion.pluginConfigurator",BepInDependency.DependencyFlags.HardDependency)]
public class Plugin : BaseUnityPlugin 
{
    internal static new ManualLogSource Logger;
    public static PluginConfigurator config;

    bool alreadyAddedEnemy;
    
    private void Awake()
    {
        // Plugin startup logic
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

        var harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        harmony.PatchAll();

        config = Configurator.CreateConfigurator();

        SceneManager.sceneLoaded += OnSceneLoad;
    }

    private void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        if(!alreadyAddedEnemy)
        {
            //adds to bestiary, spawner arm, and cg . . .
            //we do this on onsceneload  because it causes the game to hang for ~10 minutes if done in Awake()
            AddEnemy();
            alreadyAddedEnemy = true;
        }
    }

    //adds to bestiary, spawner arm, and cg . . .
    void AddEnemy()
    {
        //add to spawner arm/bestiary
        AssetBundle bundle = BundleTool.Load("main.bundle");

        SpawnableObject warriorBestiary = bundle.LoadAsset<SpawnableObject>("Assets/UKButtercup/Mods/WarriorOfThePeople/Data/Warrior Bestiary.asset");

        SpawnableObjectsDatabase bestiary = Addressables.LoadAssetAsync<SpawnableObjectsDatabase>("Assets/Data/Bestiary Database.asset").WaitForCompletion();
        SpawnableObjectsDatabase sandbox = Addressables.LoadAssetAsync<SpawnableObjectsDatabase>("Assets/Data/Sandbox/Spawnable Objects Database.asset").WaitForCompletion();

        bestiary.enemies = [.. bestiary.enemies, warriorBestiary];
        sandbox.enemies = [.. sandbox.enemies, warriorBestiary];

        Logger.LogInfo("Added Warrior to bestiary/spawner arm !!! jajajajaja");

        //add to cybergrind
        EndlessEnemy warriorEndless = bundle.LoadAsset<EndlessEnemy>("Assets/UKButtercup/Mods/WarriorOfThePeople/Data/Warrior Endless.asset");

        PrefabDatabase endless = Addressables.LoadAssetAsync<PrefabDatabase>("Assets/Data/Cyber Grind Patterns/Data/Prefab Database.asset").WaitForCompletion();
        endless.meleeEnemies = [.. endless.meleeEnemies, warriorEndless];

        Logger.LogInfo("Added Warrior to Cybergrind !!! jajajajaja");

        bundle.Unload(false);
    }
}
