using UnityEngine;
using UnityEngine.SceneManagement;

public static class GerenciarCenas {
    public static void TrocarMundo(string mundo) {
        SceneManager.LoadScene(mundo, LoadSceneMode.Single);
    }
    public static void CarregarMundo(string mundo) {
        SceneManager.LoadScene(mundo, LoadSceneMode.Additive);
    }
    public static void Descarregar_TelaInicial() {
        SceneManager.UnloadSceneAsync("TelaInicial");
    }
    public static bool VerificarCena(string mundo) {
        return SceneManager.GetSceneByName(mundo).isLoaded;
    }
    public static GameObject[] PegarRaizCena(string mundo) {
        return SceneManager.GetSceneByName(mundo).GetRootGameObjects();
    }
}