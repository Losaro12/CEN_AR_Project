using UnityEngine;

/// <summary>
/// Va en un GameObject vacío de la escena del escáner. Conecta el botón
/// "Restaurar" a OnRestaurarClick(). Busca solo todos los RestaurarSatelite
/// de la escena, así si agregan más satélites no hay que tocar nada aquí.
/// </summary>
public class RestaurarManager : MonoBehaviour
{
    public void OnRestaurarClick()
    {
        RestaurarSatelite[] satelites =
            FindObjectsByType<RestaurarSatelite>(FindObjectsSortMode.None);

        foreach (RestaurarSatelite satelite in satelites)
            satelite.Restaurar();
    }
}