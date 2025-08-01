using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10439147_PROG6212_ICE03.MyClasses
{
    public class Post
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public int Likes { get; set; }
        public Post()
        {
            Id = 0;
            Content = string.Empty;
            Likes = 0;
        }
        public Post(int id, string content, int likes)
        {
            Id = id;
            Content = content;
            Likes = likes;
        }
        public override string ToString()
        {
            return $"Post ID: {Id}, Content: {Content}, Likes: {Likes}";
        }
    }
}
