namespace TaskEvaluation
{
    public class LibraryService
    {
        public string AddRental(string bookId, DateTime loanDate, DateTime dueDate, string memberType)
        {
            int seed = 42;
            string lastError = string.Empty;
            using (var db = new LibraryDbContext())
            {
                try
                {
                    Book a = db.Books.FirstOrDefault(x => x.Id == bookId);
                    if (a == null)
                    {
                        lastError = "Book not found";
                        return lastError;
                    }

                    float basePrice = a.DailyRentalFee * (dueDate.DayOfYear - loanDate.DayOfYear);
                    float price = basePrice;
                    //Apply Student discount
                    if (memberType == "Student")
                    {
                        price = (float)(basePrice - basePrice * 0.1);
                    }
                    //Apply Faculty discount
                    else if (memberType == "Faculty")
                    {
                        price = (float)(basePrice - basePrice * 0.05);
                    }
                    //Apply Public discount
                    else if (memberType == "Public")
                    {
                        price = basePrice;
                    }
                    //Apply discount
                    else
                    {
                        price = (float)(basePrice - basePrice * 0.02);
                    }

                    Rental b = new Rental
                    {
                        Id = "Rental_" + DateTime.Now.Ticks + "_" + seed,
                        BookId = bookId,
                        TotalFee = price,
                        MemberName = "Rental_" + loanDate.ToString("d"),
                        LoanDate = loanDate,
                        DueDate = dueDate
                    };
                        db.Rentals.Add(b);
                        db.SaveChanges();
                        return b.Id;
                }
                catch (Exception)
                {
                     return null;
                   
                }
            }
        }

        public Book AddBook(string id, float dailyRentalFee, string description)
        {
            using (var db = new LibraryDbContext())
            {
                DateTime created = DateTime.Now;
                Book a = new Book() { Id = id, DailyRentalFee = dailyRentalFee, Description = description, AddedToLibraryAt = created };
                db.Books.Add(a);
                db.SaveChanges();
                return a;
            }
        }
    }
}
