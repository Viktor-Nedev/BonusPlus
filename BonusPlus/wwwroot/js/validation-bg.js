// Българските текстове на jQuery Validation за проверките, които идват от самия браузър.
jQuery.extend(jQuery.validator.messages, {
    required: 'Полето е задължително.',
    email: 'Въведете валиден имейл.',
    number: 'Въведете число.',
    digits: 'Въведете цяло число.',
    date: 'Въведете валидна дата.',
    step: jQuery.validator.format('Въведете стойност, кратна на {0}.'),
    min: jQuery.validator.format('Стойността трябва да е поне {0}.'),
    max: jQuery.validator.format('Стойността може да е най-много {0}.')
});
