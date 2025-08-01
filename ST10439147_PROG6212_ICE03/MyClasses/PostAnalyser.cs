using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace ST10439147_PROG6212_ICE03.MyClasses
{
    public class PostAnalyser
    {
        private List<Post> posts;

        public PostAnalyser()
        {
            posts = PostRepository.GetSamplePosts();
        }

        // A. Count the total number of posts
        public void DisplayTotalPosts()
        {
            int totalPosts = posts.Count;
            Console.WriteLine($"Total number of posts: {totalPosts}");
        }

        // B. Find the post with the most likes
        public void DisplayMostLikedPost()
        {
            var mostLikedPost = posts.OrderByDescending(p => p.Likes).FirstOrDefault();
            Console.WriteLine($"\nMost liked post:\n{mostLikedPost}");
        }

        // C. List all posts that contain the word "morning"
        public void DisplayPostsContainingMorning()
        {
            var morningPosts = posts.Where(p => p.Content.ToLower().Contains("morning")).ToList();

            foreach (var post in morningPosts)
            {
                Console.WriteLine(post);
            }
        }

        // D. Calculate the average number of likes per post
        public void DisplayAverageLikes()
        {
            double averageLikes = posts.Average(p => p.Likes);
            Console.WriteLine($"\nAverage number of likes per post: {averageLikes:F2}");
        }

        // E. Display the top 3 most liked posts
        public void DisplayTop3MostLikedPosts()
        {
            var top3Posts = posts.OrderByDescending(p => p.Likes).Take(3).ToList();

            Console.WriteLine("\nTop 3 most liked posts:");
            foreach (var post in top3Posts)
            {
                Console.WriteLine(post);
            }
        }
    }
}
