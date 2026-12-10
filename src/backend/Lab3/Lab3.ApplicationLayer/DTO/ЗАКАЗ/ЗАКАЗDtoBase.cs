namespace Lab3.ApplicationLayer.DTO.ЗАКАЗ
{
    using System;
    using Lab3;

    /// <summary>
    /// Базовое DTO для ЗАКАЗ.
    /// </summary>
    public class ЗАКАЗDtoBase
    {
        /// <summary>
        /// Id.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Заполняет ДТО данными из переданного объекта.
        /// </summary>
        /// <param name="source">Объект с данными.</param>
        /// <returns>Полученное ДТО.</returns>
        public virtual ЗАКАЗDtoBase FillFromClass(ЗАКАЗ source)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Заполняет переданный объект данными из ДТО.
        /// </summary>
        /// <param name="destination">Объект для обновления.</param>
        public virtual void UpdateFromDto(ЗАКАЗ destination)
        {
            throw new NotImplementedException();
        }
    }
}
