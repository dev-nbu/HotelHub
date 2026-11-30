namespace HotelHub.Data {
    // who is written to the audit fields when there is no logged-in user (seeders, import, background jobs)
    // audit columns have no FK, so no AspNetUsers row is needed
    public static class SystemUser {
        public static readonly Guid Id = new("00000000-0000-0000-0000-000000000001");
    }
}
