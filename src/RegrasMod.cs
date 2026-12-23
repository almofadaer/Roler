namespace MeuPluginImpostor;

public static class RegrasMod
{
    public record Zona(float X1, float Y1, float X2, float Y2);

    public static readonly Zona SalaSegura = new(470f, 270f, 730f, 460f);

    public static bool EstaNaSalaSegura(float x, float y)
        => x >= SalaSegura.X1 && x <= SalaSegura.X2 && y >= SalaSegura.Y1 && y <= SalaSegura.Y2;

    public static ResultadoKill AvaliarKill(
        bool atacanteEhImpostor,
        bool atacanteEhXerife,
        bool alvoEhImpostor,
        float ax, float ay,
        float tx, float ty)
    {
        if (EstaNaSalaSegura(ax, ay) || EstaNaSalaSegura(tx, ty))
            return ResultadoKill.BloqueadoSalaSegura;

        if (atacanteEhImpostor)
            return alvoEhImpostor ? ResultadoKill.IgnoradoMesmoTime : ResultadoKill.EliminarAlvo;

        if (atacanteEhXerife)
            return alvoEhImpostor ? ResultadoKill.EliminarAlvo : ResultadoKill.MatarXerife;

        return ResultadoKill.Negado;
    }
}

public enum ResultadoKill
{
    Negado,
    IgnoradoMesmoTime,
    BloqueadoSalaSegura,
    EliminarAlvo,
    MatarXerife
}
