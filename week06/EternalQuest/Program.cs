using System;

/*
 * EXCEEDING REQUIREMENTS (creativity):
 * 1. Levels and titles: every 1000 points is a new level, with titles from Novice up
 *    to Legend. The menu shows your level and a progress bar to the next level, and
 *    a "LEVEL UP!" message appears when you cross a level.
 * 2. Negative goals: a fourth goal type (NegativeGoal) for bad habits. Recording one
 *    costs points. The score never drops below 0.
 * 3. Completion celebration: finishing a simple or checklist goal shows a message.
 * 4. Input validation: numbers are re-prompted until valid, and a corrupted save file
 *    is handled with a friendly message instead of crashing.
 */
class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}