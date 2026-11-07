using System.Collections;

public static class DadosGlobais {
    // Distancia de Renderização
    public static float Qualidade = 60;
    public static float DisRender = 35;

    // Sons
    public static float VolumeMusica = 0.8f;
    public static float VolumeSonsFundo = 0.6f;
    public static float VolumeEfeitos = 1.0f;

    // Escolha entre Tour_Guiado ou Exploração_Livre 
    public static bool Tour_Guiado = false;

    // Objs que serão desativados quando ir para a tela inicial
    public static ArrayList ObjsDes = new ArrayList();
}