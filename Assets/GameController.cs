using UnityEngine;

public static class GameController
{
    private static int collectableCount;

    public static int score;       // defesas / coletáveis pegos
    public static int lives;       // vidas restantes
    public static float timer;     // tempo restante em segundos
    public static float tempoFinal; // salvo quando o jogo acaba

    // Jogo acaba quando coletou tudo, perdeu todas as vidas OU o tempo zerou
    public static bool gameOver =>
        collectableCount <= 0 || lives <= 0 || timer <= 0f;

    public static void Init()
    {
        collectableCount = 16;
        score = 0;
        lives = 3;
        timer = 60f;
        tempoFinal = 0f;
    }

    public static void Collect()
    {
        collectableCount--;
        score++;
    }

    public static void TakeDamage()
    {
        lives--;
    }

    // Chamado pelo UIManager a cada FixedUpdate para contar o tempo
    public static void Tick(float deltaTime)
    {
        if (gameOver) return;
        timer -= deltaTime;
        if (timer < 0f) timer = 0f;
    }
}