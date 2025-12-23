window.todoStorage = {
    guardarTareas: function(tareas) {
        try {
            localStorage.setItem('tareas', JSON.stringify(tareas));
        } catch (error) {
            console.error('Error al guardar tareas:', error);
        }
    },
    getTareas: function() {
        try {
            const tareasJson = localStorage.getItem('tareas');
            if (tareasJson) {
                const parsed = JSON.parse(tareasJson);
                // Asegurarse de que siempre devolvemos un array
                if (Array.isArray(parsed)) {
                    return parsed;
                }
                return [];
            }
            return [];
        } catch (error) {
            console.error('Error al cargar tareas:', error);
            return [];
        }
    },
    focusInput: function(element) {
        if (element) {
            element.focus();
            element.select();
        }
    }
};

