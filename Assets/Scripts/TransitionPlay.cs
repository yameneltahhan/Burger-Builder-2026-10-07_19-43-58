
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TransitionPlay : MonoBehaviour
{
    [Header("Panneau du menu")]
    public RectTransform panneauLogo;

    [Header("Animation")]
    public float dureeZoom = 0.7f;
    public float facteurZoom = 3.5f;
    public float dureeFondu = 0.25f;

    [Header("Couleur de transition")]
    public Color couleurFond = new Color(0.95f, 0.52f, 0.09f, 1f);

    private CanvasGroup fondu;
    private bool transitionEnCours = false;

    void Awake()
    {
        // Conserver la transition pendant le changement de scène.
        DontDestroyOnLoad(gameObject);

        // Créer un Canvas au-dessus des scènes.
        GameObject canvasObjet = new GameObject(
            "Canvas Transition",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        canvasObjet.transform.SetParent(transform, false);

        Canvas canvas = canvasObjet.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 30000;

        // Créer un fond orange qui couvre tout l'écran.
        GameObject fond = new GameObject(
            "Fond Orange",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(CanvasGroup)
        );

        fond.transform.SetParent(canvasObjet.transform, false);

        RectTransform rect = fond.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        fond.GetComponent<Image>().color = couleurFond;

        fondu = fond.GetComponent<CanvasGroup>();
        fondu.alpha = 0f;
        fondu.blocksRaycasts = false;
    }

    // Cette méthode sera appelée par le bouton Play.
    public void LancerJeu()
    {
        if (transitionEnCours || panneauLogo == null)
            return;

        StartCoroutine(AnimerEtCharger());
    }

    IEnumerator AnimerEtCharger()
    {
        transitionEnCours = true;
        fondu.blocksRaycasts = true;

        // 1. Agrandir progressivement le panneau.
        Vector3 tailleInitiale = panneauLogo.localScale;
        Vector3 tailleFinale = tailleInitiale * facteurZoom;

        float temps = 0f;

        while (temps < dureeZoom)
        {
            temps += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(temps / dureeZoom);
            t = t * t * (3f - 2f * t);

            panneauLogo.localScale = Vector3.Lerp(
                tailleInitiale, tailleFinale, t
            );

            yield return null;
        }

        // 2. Faire apparaître le fond orange.
        temps = 0f;

        while (temps < dureeFondu)
        {
            temps += Time.unscaledDeltaTime;
            fondu.alpha = Mathf.Clamp01(temps / dureeFondu);
            yield return null;
        }

        fondu.alpha = 1f;

        // 3. Charger le gameplay.
        Time.timeScale = 1f;

        AsyncOperation chargement =
            SceneManager.LoadSceneAsync("BurgerGame");

        while (!chargement.isDone)
            yield return null;

        // 4. Faire disparaître le fond orange.
        temps = 0f;

        while (temps < dureeFondu)
        {
            temps += Time.unscaledDeltaTime;

            fondu.alpha = 1f -
                Mathf.Clamp01(temps / dureeFondu);

            yield return null;
        }

        // Nettoyer l'objet une fois la transition terminée.
        Destroy(gameObject);
    }
}
