using UnityEngine;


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
