


// Fábrica Abstracta
interface ModalidadFactory {
    Guia crearGuia();
    Examen crearExamen();
}

// Productos abstractos
interface Guia {
    void mostrarGuia();
}

interface Examen {
    void aplicarExamen();
}

// Modalidad Híbrida
class GuiaHibrida implements Guia {
    @Override
    public void mostrarGuia() {
        System.out.println("Guía en Modalidad Híbrida (semipresencial)");
    }
}

class ExamenMixto implements Examen {
    @Override
    public void aplicarExamen() {
        System.out.println("Se aplica Examen Mixto");
    }
}
