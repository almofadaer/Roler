namespace MeuPluginImpostor;

public sealed class MeuPlugin
{
    public const string Nome = "HydraModServer";
    public const string Versao = "0.1.0";

    // Chame este método a partir do hook de tentativa de kill do seu servidor
    public static ResultadoKill ProcessarTentativaKill(
        bool atacanteEhImpostor,
        bool atacanteEhXerife,
        bool alvoEhImpostor,
        float ax, float ay,
        float tx, float ty)
    {
        return RegrasMod.AvaliarKill(
            atacanteEhImpostor,
            atacanteEhXerife,
            alvoEhImpostor,
            ax, ay,
            tx, ty
        );
    }
}
