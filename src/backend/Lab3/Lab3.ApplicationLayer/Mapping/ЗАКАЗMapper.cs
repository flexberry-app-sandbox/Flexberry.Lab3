namespace Lab3.ApplicationLayer.Mapping
{
    using System;
    using Lab3;
    using Lab3.ApplicationLayer.DTO.ЗАКАЗ;

    /// <summary>
    /// Статический маппер для преобразования между сущностью <see cref="ЗАКАЗ"/> и её DTO.
    /// </summary>
    public static class ЗАКАЗMapper
    {
        /// <summary>
        /// Преобразует <see cref="ЗАКАЗ"/> в указанный DTO.
        /// </summary>
        /// <typeparam name="TDto">Тип DTO.</typeparam>
        /// <param name="source">Исходная сущность.</param>
        /// <returns>Указанный DTO.</returns>
        public static TDto MapToDto<TDto>(this ЗАКАЗ source)
            where TDto : ЗАКАЗDtoBase, new()
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            TDto result = new TDto();

            return (TDto)result.FillFromClass(source);
        }

        /// <summary>
        /// Обновляет поля сущности <see cref="ЗАКАЗ"/> по данным из DTO.
        /// </summary>
        /// <typeparam name="TDto">Тип DTO.</typeparam>
        /// <param name="destination">Сущность, которую нужно обновить.</param>
        /// <param name="source">DTO с новыми значениями.</param>
        public static void UpdateFromDto<TDto>(this ЗАКАЗ destination, TDto source)
            where TDto : ЗАКАЗDtoBase
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (destination == null)
            {
                throw new ArgumentNullException(nameof(destination));
            }

            source.UpdateFromDto(destination);
        }
    }
}
