using System;

/*
Hannah Ramirez
03/11/2026
 * EXCEEDING REQUIREMENTS / CREATIVITY REPORT:
 * 1. Leveling & Rank Title System: Added a dynamic leveling system in GoalManager where the user 
 *    levels up every 1,000 points and unlocks custom titles (e.g., Novice Seeker, Scripture Scholar, 
 *    Eternal Champion) along with a Level Up celebration message.
 * 2. NegativeGoal Class: Created a fourth derived class called NegativeGoal to help users overcome 
 *    bad habits. Recording a NegativeGoal deducts points from the user's total score and displays 
 *    a warning indicator [!] in the goal list.
 */

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}