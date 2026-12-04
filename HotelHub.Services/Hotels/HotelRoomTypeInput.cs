using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HotelHub.Services.Hotels {
    public class HotelRoomTypeInput {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "Избери тип стая.")]
        public Guid? RoomTypeId { get; set; }

        [Required(ErrorMessage = "Въведи цена.")]
        [Range(0, 99999999.99, ErrorMessage = "Цената трябва да е положителна.")]
        public decimal? PricePerNight { get; set; }

        // inactive: the hotel no longer sells this type; a new one is always active
        public bool IsActive { get; set; } = true;
    }
}
