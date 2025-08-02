using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using HPCakes.pattern;
using System.IO;
using System.Xml.Linq;

namespace HPCakes.Controllers
{
    public class BlogController : Controller
    {
        private readonly cakeshopEntities _db;
        private readonly ICommentRepository _commentRepository;

        public BlogController()
        {
            _db = new cakeshopEntities();
            _commentRepository = new CommentRepository(_db);
        }

        public ActionResult Blogs()
        {
            return View();
        }

        public ActionResult BlogsDetail(long id)
        {
            ViewBag.NewsId = id;
            var v = _db.news.FirstOrDefault(t => t.id == id);
            return View(v);
        }

        public ActionResult getBlogs(int? page)
        {
            ViewBag.meta = "tin-tuc";
            int pageSize = 2;
            int pageNumber = page ?? 1;
            var news = _db.news.Where(t => t.hide == true).OrderByDescending(t => t.order).ToList();
            IPagedList<news> pagedProducts = news.ToPagedList(pageNumber, pageSize);
            return PartialView(pagedProducts);
        }

        public ActionResult getBlogCate()
        {
            ViewBag.meta = "san-pham";
            var categories = _db.categories.Where(t => t.hide == true).OrderBy(t => t.order).ToList();
            return PartialView(categories);
        }

        public ActionResult getRecentBlog()
        {
            ViewBag.meta = "tin-tuc";
            var recentBlogs = _db.news.Where(t => t.hide == true).OrderBy(t => t.order).ToList();
            return PartialView(recentBlogs);
        }

        public ActionResult getBlogComment(long? id)
        {
            ViewBag.id = id;
            var comments = _commentRepository.GetCommentsByNewsId((int)id);
            return PartialView(comments);
        }

        public ActionResult getBlogSaveComment()
        {
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult getBlogSaveComment([Bind(Include = "id,news_id,reply_id,username,img,email,message,order,hide,datebegin")] news_comments comment, HttpPostedFileBase img)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (img != null)
                    {
                        string filename = DateTime.Now.ToString("dd-MM-yy-hh-mm-ss-") + img.FileName;
                        string path = Path.Combine(Server.MapPath("~/Content/upload/img/comment"), filename);
                        img.SaveAs(path);
                        comment.img = filename;
                    }
                    else
                    {
                        comment.img = "comment/comment-1.jpg";
                    }

                    

                    _commentRepository.AddComment(comment);

                    var news = _db.news.FirstOrDefault(n => n.id == comment.news_id);
                    if (news != null)
                    {
                        string returnUrl = $"/tin-tuc/{news.meta}/{news.id}";
                        return Redirect(returnUrl);
                    }
                }
            }
            catch (Exception ex)
            {
                return Content($"<script>alert('Failed to submit comment: {ex.Message}'); window.location = '/tin-tuc';</script>");
            }

            return Content("<script>alert('Successed to submit comment.'); window.location = '/tin-tuc';</script>");
        }
    }
}
