using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("Unboxing the TrailMaster 3000 Hiking Pack", "OutdoorOllie", 612);
        video1.AddComment(new Comment("Jenna R.", "Those side pockets look super handy."));
        video1.AddComment(new Comment("Marcus T.", "Does it fit a 3L water bladder?"));
        video1.AddComment(new Comment("HikeWithHannah", "Bought one after watching this. No regrets!"));
        videos.Add(video1);

        Video video2 = new Video("5 Budget Kitchen Gadgets Worth Buying", "CookingWithKai", 845);
        video2.AddComment(new Comment("Leo P.", "The garlic press alone changed my life."));
        video2.AddComment(new Comment("Amanda S.", "Where did you get the cutting board?"));
        video2.AddComment(new Comment("Chef Dan", "Great picks, especially the scale."));
        video2.AddComment(new Comment("Riley M.", "Can you do a part two?"));
        videos.Add(video2);

        Video video3 = new Video("Honest Review: SoundWave Pro Earbuds", "TechTalkTina", 430);
        video3.AddComment(new Comment("Grant H.", "The battery life is what sold me."));
        video3.AddComment(new Comment("Priya K.", "How is the noise cancelling on a plane?"));
        video3.AddComment(new Comment("Sam W.", "Mine keep disconnecting from my phone."));
        videos.Add(video3);

        Video video4 = new Video("Wildlife Camera Setup for Beginners", "BackyardNature", 978);
        video4.AddComment(new Comment("Carla J.", "Caught a fox on mine the first night!"));
        video4.AddComment(new Comment("Ben O.", "What SD card size do you recommend?"));
        video4.AddComment(new Comment("Nora L.", "Super clear instructions, thank you."));
        videos.Add(video4);

        int totalComments = 0;
        Video mostCommented = videos[0];

        foreach (Video video in videos)
        {
            video.Display();
            Console.WriteLine();

            totalComments += video.GetNumberOfComments();
            if (video.GetNumberOfComments() > mostCommented.GetNumberOfComments())
            {
                mostCommented = video;
            }
        }

        Console.WriteLine("========== SUMMARY ==========");
        Console.WriteLine($"Videos tracked: {videos.Count}");
        Console.WriteLine($"Total comments: {totalComments}");
        Console.WriteLine($"Most commented: {mostCommented.GetTitle()} ({mostCommented.GetNumberOfComments()} comments)");
    }
}
