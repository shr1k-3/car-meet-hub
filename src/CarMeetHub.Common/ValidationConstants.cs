namespace CarMeetHub.Common
{
    public static class ValidationConstants
    {
        public static class User
        {
            public const int NicknameMinLength = 2;
            public const int NicknameMaxLength = 30;
        }

        public static class Brand
        {
            public const int NameMinLength = 2;
            public const int NameMaxLength = 40;
            public const int CountryMinLength = 2;
            public const int CountryMaxLength = 40;
        }

        public static class City
        {
            public const int NameMinLength = 2;
            public const int NameMaxLength = 50;
        }

        public static class Car
        {
            public const int ModelMinLength = 1;
            public const int ModelMaxLength = 50;
            public const int ColorMinLength = 3;
            public const int ColorMaxLength = 30;
            public const int DescriptionMaxLength = 1000;
            public const int ImageUrlMaxLength = 2048;

            public const int YearMin = 1886;
            public const int YearMax = 2100;
            public const int HorsepowerMin = 1;
            public const int HorsepowerMax = 2000;
        }

        public static class Meet
        {
            public const int TitleMinLength = 5;
            public const int TitleMaxLength = 80;
            public const int DescriptionMinLength = 20;
            public const int DescriptionMaxLength = 2000;
            public const int AddressMinLength = 5;
            public const int AddressMaxLength = 150;
            public const int MaxAttendeesMin = 2;
            public const int MaxAttendeesMax = 1000;
        }

        public static class Comment
        {
            public const int ContentMinLength = 2;
            public const int ContentMaxLength = 500;
        }
    }
}
