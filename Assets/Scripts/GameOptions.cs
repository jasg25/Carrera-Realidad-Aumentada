using DilmerGames.Core.Singletons;
// using Niantic.ARDK.Extensions.Meshing; // <--- COMENTADO PARA QUE NO DE ERROR
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOptions : Singleton<GameOptions>
{
    private bool meshVisibilityOn = true;

    // [SerializeField] // <--- COMENTADO
    // private ARMeshManager arMeshManager; // <--- COMENTADO: Ya no existe este tipo de dato

    public void ToggleMeshVisibility(Button button)
    {
        // Esta linea daba error porque arMeshManager ya no existe, asi que la desactivamos:
        // arMeshManager.SetUseInvisibleMaterial(meshVisibilityOn); 

        meshVisibilityOn = !meshVisibilityOn;

        button.GetComponentInChildren<TextMeshProUGUI>().text = meshVisibilityOn ?
            "MESHING ON" : "MESHING OFF";
    }
}