using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Izad.Models;
public class BorrowedBooks
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book Book { get; set; }
    public int MemberId { get; set; }
    public Member Member { get; set; }
    public DateTime BorrowedDate { get; set; }
    public DateTime DueDate { get; set; }
}
