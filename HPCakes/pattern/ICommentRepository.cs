using HPCakes.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace HPCakes.pattern
{
    public interface ICommentRepository
    {
        void AddComment(news_comments comment);
        news_comments GetCommentById(int id);
        IEnumerable<news_comments> GetCommentsByNewsId(int newsId);
    }
}
