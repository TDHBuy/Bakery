using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;

namespace HPCakes.pattern
{
    public class CommentRepository : ICommentRepository
    {
        private readonly cakeshopEntities _db;

        public CommentRepository(cakeshopEntities db)
        {
            _db = db;
        }

        // Thêm một bình luận mới
        public void AddComment(news_comments comment)
        {
            if (comment == null)
                throw new ArgumentNullException(nameof(comment));
            comment.datebegin = DateTime.Now;
            comment.hide = true;
            comment.order = 1;
            comment.news_id = comment.id;
            _db.news_comments.Add(comment);
            _db.SaveChanges();
            
        }

        // Lấy bình luận theo ID
        public news_comments GetCommentById(int id)
        {
            return _db.news_comments
                     .Include(c => c.news_comments1)  // Lấy luôn các bình luận con (nếu có)
                     .FirstOrDefault(c => c.id == id);
        }

        // Lấy danh sách bình luận theo bài viết (chỉ lấy comment gốc, không lấy replies)
        public IEnumerable<news_comments> GetCommentsByNewsId(int newsId)
        {
            return _db.news_comments
                     .Where(c => c.news_id == newsId && c.reply_id == null) // Chỉ lấy comment chính, không lấy replies
                     .Include(c => c.news_comments1) // Lấy kèm replies
                     .OrderBy(c => c.datebegin)
                     .ToList();
        }

        // Xóa một bình luận theo ID
        public void DeleteComment(int id)
        {
            var comment = _db.news_comments.Find(id);
            if (comment != null)
            {
                _db.news_comments.Remove(comment);
                _db.SaveChanges();
            }
        }

        // Cập nhật một bình luận
        public void UpdateComment(news_comments comment)
        {
            if (comment == null)
                throw new ArgumentNullException(nameof(comment));

            _db.Entry(comment).State = EntityState.Modified;
            _db.SaveChanges();
        }
    }
}
