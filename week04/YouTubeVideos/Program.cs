List<Video> videos = new List<Video>();

Video video1 = new Video("Learning C# in 10 Minutes", "CodeWithAna", 600);
video1.AddComment(new Comment("Sam", "Great explanation, thank you!"));
video1.AddComment(new Comment("Priya", "I finally understand classes."));
video1.AddComment(new Comment("Jordan", "Can you make one about lists?"));

Video video2 = new Video("Unboxing the New Trail Shoes", "GearReview", 450);
video2.AddComment(new Comment("Maya", "These look super comfortable."));
video2.AddComment(new Comment("Leo", "How do they handle wet rocks?"));
video2.AddComment(new Comment("Chen", "Subscribed for more reviews!"));

Video video3 = new Video("Best Camping Spots This Summer", "OutdoorsWithMike", 780);
video3.AddComment(new Comment("Zoe", "That lake looks amazing."));
video3.AddComment(new Comment("Ravi", "Adding these to my bucket list."));
video3.AddComment(new Comment("Ella", "Do you need a permit for the second spot?"));

videos.Add(video1);
videos.Add(video2);
videos.Add(video3);

foreach (Video video in videos)
{
    Console.WriteLine($"Title: {video.GetTitle()}");
    Console.WriteLine($"Author: {video.GetAuthor()}");
    Console.WriteLine($"Length: {video.GetLengthInSeconds()} seconds");
    Console.WriteLine($"Number of comments: {video.GetNumberOfComments()}");
    Console.WriteLine("Comments:");

    foreach (Comment comment in video.GetComments())
    {
        Console.WriteLine($"  {comment.GetName()}: {comment.GetText()}");
    }

    Console.WriteLine();
}