using UnityEngine;
// using FairyGUI; // Commented out until FairyGUI package is installed

namespace GameFramework
{
    // Mock class for compilation without FairyGUI
    public class FairyGUIAdapter // : UIPackage.IObjectFactory
    {
        public static void Initialize()
        {
            // UIPackage.customLoader = LoadPackageAsync;
            Debug.Log("[FairyGUIAdapter] Initialized (Mock)");
        }

        // Implementation of async loader would go here
        // matching the new AssetManager interface
    }
}
