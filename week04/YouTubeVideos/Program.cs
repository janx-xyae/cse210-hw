using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video yoga = new Video("10 Minute Morning Yoga Stretch", "YogaWithAdriene", 615);
        yoga.AddComment(new Comment("Sarah M.", "This was the exact stretch I needed before work!"));
        yoga.AddComment(new Comment("FitnessFan99", "Love that mat you're using, what brand is it?"));
        yoga.AddComment(new Comment("Charls K.", "Day 5 of doing this every morning. Feeling great. Thanks for your help! <3"));
        videos.Add(yoga);

        Video laptop = new Video("Unboxing the New UltraBook Pro", "TechReviewsDaily", 840);
        laptop.AddComment(new Comment("Tomrrowman", "How is the keyboard travel compared to last year's model?"));
        laptop.AddComment(new Comment("Elena R.", "I just ordered mine yesterday after watching this review."));
        laptop.AddComment(new Comment("GuySensei", "Great breakdown of the battery life tests."));
        laptop.AddComment(new Comment("Alex T.", "That matte screen finish looks amazing."));
        videos.Add(laptop);

        Video bread = new Video("Easy Homemade Sourdough Bread", "ArtisanBaker", 1250);
        bread.AddComment(new Comment("GojoLover", "My first loaf turned out so crispy! Thank you!"));
        bread.AddComment(new Comment("HarveyAndMike", "Great tip on the hydration percentage."));
        bread.AddComment(new Comment("Hannah R.", "Can I use whole wheat flour for half of this recipe?"));
        videos.Add(bread);

        Console.WriteLine("YouTube Videos\n");

        foreach (Video video in videos)
        {
            video.DisplayVideoDetails();
            Console.WriteLine();
        }
    }
}