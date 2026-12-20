public static class GameState
{
	public const int MaxLives = 3;

	public static int Lives = MaxLives;

	public static void Reset()
	{
		Lives = MaxLives;
	}
}
