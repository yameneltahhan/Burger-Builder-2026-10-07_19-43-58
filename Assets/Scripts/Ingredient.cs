
using UnityEngine;

public class Ingredient : MonoBehaviour
{
    public Vector3 positionBurger;
    public BurgerManager burgerManager;

    private void OnMouseDown()
    {
        // Chercher le BurgerManager si nécessaire
        if (burgerManager == null)
        {
            burgerManager = FindFirstObjectByType<BurgerManager>(
                FindObjectsInactive.Exclude
            );
        }

        // Ne rien faire si le gestionnaire est absent
        if (burgerManager == null)
        {
            Debug.LogWarning("BurgerManager introuvable !");
            return;
        }

        // Bloquer les clics pendant l'introduction
        // et lorsque BurgerManager est désactivé
        if (!burgerManager.isActiveAndEnabled)
        {
            return;
        }

        // Ajouter l'ingrédient uniquement pendant le jeu
        Debug.Log("Ingredient clicked: " + gameObject.name);
        burgerManager.AddIngredient(this);
    }
}
