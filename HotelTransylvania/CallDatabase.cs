namespace HotelTransylvania
{
    internal class CallDatabase
    {
        string DatabasePath = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\Users\\user\\OneDrive\\Documents\\Hotelll\\Hotel Project\\Hotel Database\\hotel_trnsyl_db.mdf\";Integrated Security=True;Connect Timeout=30";

        public string GetDatabasePath()
        {
            return DatabasePath;
        }

    }
}
