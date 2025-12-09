// Models/BookingModel.cs

using System;
using System.ComponentModel.DataAnnotations;

namespace HotelBookingSystem.Models
{
    // Класс, который передается из BookingController в представление Create.cshtml
    public class BookingModel
    {
        // ID номера, который мы бронируем (передается как hidden input)
        public int RoomId { get; set; }

        // Название и цена нужны для отображения в форме
        public string RoomName { get; set; }
        public decimal Price { get; set; }

        // Поля, которые заполняет пользователь

        [Required(ErrorMessage = "RequiredCheckInDate")]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "RequiredCheckOutDate")]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; }
    }
}