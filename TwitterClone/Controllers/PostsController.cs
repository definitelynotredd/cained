using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TwitterClone.Data;
using TwitterClone.Models;

namespace TwitterClone.Controllers
{
    public class PostsController : Controller
    {
        private readonly AppDbContext _context;

        public PostsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var posts = _context.Posts.ToList();
            return View(posts);
        }

        [HttpPost]
        public IActionResult Create(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return RedirectToAction("Index");
            }

            var post = new Post { Content = content };
            _context.Posts.Add(post);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }


        public IActionResult Delete(int id)
        {
            var post = _context.Posts.Find(id);
            if (post != null)
            {
                _context.Posts.Remove(post);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        
        public IActionResult Edit(int id)
        {
            var post = _context.Posts.Find(id);
            if (post == null)
            {
                return NotFound();
            }

            return View(post);
        }

        
        [HttpPost]
        public IActionResult Edit(Post updatedPost)
        {
            var post = _context.Posts.Find(updatedPost.Id);
            if (post == null)
            {
                return NotFound();
            }

            post.Content = updatedPost.Content;
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}


