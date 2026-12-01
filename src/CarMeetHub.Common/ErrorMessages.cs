namespace CarMeetHub.Common
{
    public static class ErrorMessages
    {
        public const string RequiredField = "Полето „{0}“ е задължително.";
        public const string StringLengthMessage = "Полето „{0}“ трябва да е между {2} и {1} символа.";
        public const string MaxLengthMessage = "Полето „{0}“ може да съдържа най-много {1} символа.";
        public const string RangeMessage = "Стойността на „{0}“ трябва да е между {1} и {2}.";
        public const string InvalidUrl = "Моля, въведете валиден URL адрес.";
        public const string FutureDate = "Датата на срещата трябва да е в бъдещето.";

        public const string BrandNotFound = "Марката не съществува.";
        public const string BrandExists = "Вече съществува марка с това име.";
        public const string BrandHasCars = "Марката не може да бъде изтрита, защото има свързани автомобили.";

        public const string CityNotFound = "Градът не съществува.";
        public const string CityExists = "Вече съществува град с това име.";
        public const string CityHasMeets = "Градът не може да бъде изтрит, защото има свързани срещи.";

        public const string CarNotFound = "Автомобилът не съществува.";
        public const string CarYearInFuture = "Годината на производство не може да е в бъдещето.";

        public const string MeetNotFound = "Срещата не съществува.";
        public const string MeetIsFull = "Няма свободни места за тази среща.";
        public const string MeetAlreadyJoined = "Вече сте записани за тази среща.";
        public const string MeetNotJoined = "Не сте записани за тази среща.";
        public const string MeetInPast = "Срещата вече е минала.";
        public const string OrganizerCannotJoin = "Организаторът участва автоматично в срещата.";
        public const string MaxAttendeesTooLow = "Максималният брой участници не може да е по-малък от броя на вече записаните.";

        public const string CommentNotFound = "Коментарът не съществува.";

        public const string UserNotFound = "Потребителят не съществува.";
        public const string NotAuthorized = "Нямате права за това действие.";
    }
}
