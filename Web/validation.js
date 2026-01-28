// validation.js - Validación de entrada en el cliente

class ClientValidator {
    /**
     * Valida un nombre de usuario
     * @param {string} username - Nombre de usuario a validar
     * @returns {object} - Objeto con isValid y error message
     */
    static validateUsername(username) {
        if (!username || username.trim().length === 0) {
            return { isValid: false, message: 'El nombre de usuario no puede estar vacío' };
        }

        if (username.length < 3) {
            return { isValid: false, message: 'El nombre de usuario debe tener al menos 3 caracteres' };
        }

        // Solo permite caracteres alfanuméricos, guiones y guiones bajos
        const usernameRegex = /^[a-zA-Z0-9_-]+$/;
        if (!usernameRegex.test(username)) {
            return { isValid: false, message: 'El nombre de usuario contiene caracteres inválidos' };
        }

        return { isValid: true, message: '' };
    }

    /**
     * Valida una dirección de correo electrónico
     * @param {string} email - Email a validar
     * @returns {object} - Objeto con isValid y error message
     */
    static validateEmail(email) {
        if (!email || email.trim().length === 0) {
            return { isValid: false, message: 'El email no puede estar vacío' };
        }

        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        if (!emailRegex.test(email)) {
            return { isValid: false, message: 'El email no tiene un formato válido' };
        }

        if (email.length > 100) {
            return { isValid: false, message: 'El email no puede exceder 100 caracteres' };
        }

        return { isValid: true, message: '' };
    }

    /**
     * Valida una contraseña
     * @param {string} password - Contraseña a validar
     * @returns {object} - Objeto con isValid y error message
     */
    static validatePassword(password) {
        if (!password || password.length === 0) {
            return { isValid: false, message: 'La contraseña no puede estar vacía' };
        }

        if (password.length < 8) {
            return { isValid: false, message: 'La contraseña debe tener al menos 8 caracteres' };
        }

        if (password.length > 100) {
            return { isValid: false, message: 'La contraseña no puede exceder 100 caracteres' };
        }

        const hasUpperCase = /[A-Z]/.test(password);
        const hasLowerCase = /[a-z]/.test(password);
        const hasNumbers = /[0-9]/.test(password);
        const hasSpecialChar = /[!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?]/.test(password);

        if (!hasUpperCase || !hasLowerCase || !hasNumbers) {
            return {
                isValid: false,
                message: 'La contraseña debe incluir mayúsculas, minúsculas y números'
            };
        }

        return { isValid: true, message: '' };
    }
}

// Event listeners para validación en tiempo real
document.addEventListener('DOMContentLoaded', () => {
    const form = document.getElementById('registrationForm');
    const usernameInput = document.getElementById('username');
    const emailInput = document.getElementById('email');
    const passwordInput = document.getElementById('password');

    const usernameError = document.getElementById('usernameError');
    const emailError = document.getElementById('emailError');
    const passwordError = document.getElementById('passwordError');
    const successMessage = document.getElementById('successMessage');

    // Validación en tiempo real
    usernameInput.addEventListener('blur', () => {
        const validation = ClientValidator.validateUsername(usernameInput.value);
        if (!validation.isValid) {
            usernameError.textContent = validation.message;
            usernameError.classList.add('show');
            usernameInput.classList.add('error');
        } else {
            usernameError.classList.remove('show');
            usernameInput.classList.remove('error');
        }
    });

    emailInput.addEventListener('blur', () => {
        const validation = ClientValidator.validateEmail(emailInput.value);
        if (!validation.isValid) {
            emailError.textContent = validation.message;
            emailError.classList.add('show');
            emailInput.classList.add('error');
        } else {
            emailError.classList.remove('show');
            emailInput.classList.remove('error');
        }
    });

    passwordInput.addEventListener('blur', () => {
        const validation = ClientValidator.validatePassword(passwordInput.value);
        if (!validation.isValid) {
            passwordError.textContent = validation.message;
            passwordError.classList.add('show');
            passwordInput.classList.add('error');
        } else {
            passwordError.classList.remove('show');
            passwordInput.classList.remove('error');
        }
    });

    // Validación al enviar
    form.addEventListener('submit', (e) => {
        e.preventDefault();

        const usernameValidation = ClientValidator.validateUsername(usernameInput.value);
        const emailValidation = ClientValidator.validateEmail(emailInput.value);
        const passwordValidation = ClientValidator.validatePassword(passwordInput.value);

        let isFormValid = true;

        if (!usernameValidation.isValid) {
            usernameError.textContent = usernameValidation.message;
            usernameError.classList.add('show');
            usernameInput.classList.add('error');
            isFormValid = false;
        }

        if (!emailValidation.isValid) {
            emailError.textContent = emailValidation.message;
            emailError.classList.add('show');
            emailInput.classList.add('error');
            isFormValid = false;
        }

        if (!passwordValidation.isValid) {
            passwordError.textContent = passwordValidation.message;
            passwordError.classList.add('show');
            passwordInput.classList.add('error');
            isFormValid = false;
        }

        if (isFormValid) {
            // Aquí enviarías los datos al servidor
            console.log('Formulario válido, enviando datos al servidor...');
            successMessage.classList.add('show');
            
            // Limpiar formulario después de 2 segundos
            setTimeout(() => {
                form.reset();
                successMessage.classList.remove('show');
            }, 2000);
        }
    });
});
