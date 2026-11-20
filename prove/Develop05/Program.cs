// Eternal Quest
//
// EXCEEDING REQUIREMENTS:
// 1. Levels and ranks: every 1000 points the player levels up and earns a new
//    title (Humble Seeker, Faithful Steward, Valiant Pilgrim, and so on). The
//    current level, title and points needed for the next level show above the
//    menu, and a LEVEL UP banner appears when the player reaches a new level.
// 2. Negative goals: a fourth goal type (NegativeGoal) for bad habits. Recording
//    one subtracts points and counts how many times the player slipped.
// 3. Safer input and saving: number prompts repeat until a valid whole number is
//    entered, a finished simple or checklist goal gives no more points, and the
//    characters used as separators in the save file are removed from user text
//    so a save file can always be loaded again.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}