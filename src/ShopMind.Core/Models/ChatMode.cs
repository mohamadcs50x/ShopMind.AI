namespace ShopMind.Core.Models;

public enum ChatMode
{
    Support,    // دقیق و محافظه‌کار (Temperature پایین)
    Marketing,  // خلاق و جذاب (Temperature بالا)
    Short       // محدودیت شدید توکن برای تست FinishReason
}