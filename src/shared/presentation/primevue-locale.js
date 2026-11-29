import { watch } from 'vue';

/**
 * Textos propios de PrimeVue (contraseñas, tablas vacías, filtros, calendario, diálogos) en el idioma de la app.
 * PrimeVue trae solo inglés: se guarda ese locale completo y se le superponen las traducciones al español,
 * así cualquier clave no traducida sigue mostrando su valor original en lugar de quedar vacía.
 */
const es = {
    accept: 'Sí',
    reject: 'No',
    choose: 'Elegir',
    upload: 'Subir',
    cancel: 'Cancelar',
    completed: 'Completado',
    pending: 'Pendiente',
    clear: 'Limpiar',
    apply: 'Aplicar',
    matchAll: 'Coincidir todo',
    matchAny: 'Coincidir alguno',
    addRule: 'Agregar regla',
    removeRule: 'Quitar regla',
    today: 'Hoy',
    weekHeader: 'Sem',
    firstDayOfWeek: 1,
    dateFormat: 'dd/mm/yy',
    dayNames: ['domingo', 'lunes', 'martes', 'miércoles', 'jueves', 'viernes', 'sábado'],
    dayNamesShort: ['dom', 'lun', 'mar', 'mié', 'jue', 'vie', 'sáb'],
    dayNamesMin: ['D', 'L', 'M', 'X', 'J', 'V', 'S'],
    monthNames: ['enero', 'febrero', 'marzo', 'abril', 'mayo', 'junio', 'julio', 'agosto', 'septiembre', 'octubre', 'noviembre', 'diciembre'],
    monthNamesShort: ['ene', 'feb', 'mar', 'abr', 'may', 'jun', 'jul', 'ago', 'sep', 'oct', 'nov', 'dic'],
    chooseYear: 'Elegir año',
    chooseMonth: 'Elegir mes',
    chooseDate: 'Elegir fecha',
    prevDecade: 'Década anterior',
    nextDecade: 'Década siguiente',
    prevYear: 'Año anterior',
    nextYear: 'Año siguiente',
    prevMonth: 'Mes anterior',
    nextMonth: 'Mes siguiente',
    weak: 'Débil',
    medium: 'Media',
    strong: 'Fuerte',
    passwordPrompt: 'Ingresa una contraseña',
    emptyFilterMessage: 'Sin resultados',
    searchMessage: '{0} resultados disponibles',
    selectionMessage: '{0} elementos seleccionados',
    emptySelectionMessage: 'Ningún elemento seleccionado',
    emptySearchMessage: 'Sin resultados',
    emptyMessage: 'No hay opciones disponibles',
    fileChosenMessage: '{0} archivos',
    noFileChosenMessage: 'Ningún archivo elegido',
};

/** Aplica el idioma de vue-i18n a PrimeVue ahora y cada vez que el usuario lo cambie. */
export function syncPrimeVueLocale(app, i18n) {
    const config = app.config.globalProperties.$primevue?.config;
    if (!config) return;
    const english = { ...config.locale };
    const apply = (lang) => { config.locale = lang === 'es' ? { ...english, ...es } : { ...english }; };
    const current = i18n.global.locale;
    // vue-i18n en modo composition expone el idioma como ref; en modo legacy, como texto
    if (typeof current === 'object' && current !== null && 'value' in current) watch(current, apply, { immediate: true });
    else watch(() => i18n.global.locale, apply, { immediate: true });
}
