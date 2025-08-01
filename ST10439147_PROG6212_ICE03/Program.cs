using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ST10439147_PROG6212_ICE03.MyClasses;

namespace ST10439147_PROG6212_ICE03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PostAnalyser analyser = new PostAnalyser();

            analyser.DisplayTotalPosts();
            analyser.DisplayMostLikedPost();
            analyser.DisplayPostsContainingMorning();
            analyser.DisplayAverageLikes();
            analyser.DisplayTop3MostLikedPosts();
        }
    }
}
