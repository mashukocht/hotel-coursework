using Avalonia.Data.Converters;
using Hotel.DomainModel.Enums;
using System;
using System.Globalization;

namespace Hotel.PL.Converters;

public class EnumTranslator : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            RoomStatus.Free => "Свободен",
            RoomStatus.Occupied => "Занят",
            RoomStatus.Repair => "Ремонт",
            
            CleanStatus.Clean => "Чисто",
            CleanStatus.Dirty => "Грязно",
            
            BookingStatus.Booked => "Забронирован",
            BookingStatus.CheckedIn => "Заселен",
            BookingStatus.CheckedOut => "Выехал",
            BookingStatus.Cancelled => "Отменен",

            CleaningTaskType.intermediate => "Промежуточная",
            CleaningTaskType.checkout => "Выездная",
            CleaningTaskStatus.pending => "Ожидает",
            CleaningTaskStatus.done => "Выполнено",

            _ => value?.ToString()
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}