FROM php:8.2-fpm

# Install system dependencies including nginx and supervisor
RUN apt-get update && apt-get install -y \
    git \
    curl \
    libpng-dev \
    libonig-dev \
    libxml2-dev \
    zip \
    unzip \
    libzip-dev \
    librabbitmq-dev \
    supervisor \
    nginx \
    && docker-php-ext-install pdo pdo_mysql zip exif pcntl bcmath gd sockets

# Install PHP extensions
RUN pecl install amqp \
    && docker-php-ext-enable amqp

# Clear cache
RUN apt-get clean && rm -rf /var/lib/apt/lists/*

# Install Composer
COPY --from=composer:latest /usr/bin/composer /usr/bin/composer

# Set working directory
WORKDIR /var/www

# Copy existing application directory contents
COPY . /var/www

# Install dependencies
RUN composer install --no-interaction --optimize-autoloader --no-dev

# Set permissions for vendor and application directories
RUN chown -R www-data:www-data /var/www/storage /var/www/bootstrap/cache /var/www/vendor || true
RUN chmod -R 755 /var/www/vendor || true
RUN chmod -R 775 /var/www/storage /var/www/bootstrap/cache

# Copy nginx configuration
COPY docker/nginx/default.conf /etc/nginx/sites-available/default

# Copy supervisor configuration
COPY docker/supervisord.conf /etc/supervisor/conf.d/supervisord.conf

# Copy and use custom PHP-FPM configuration
COPY docker/php/www.conf /usr/local/etc/php-fpm.d/www.conf
# Remove any default docker php-fpm pool file that forces listen=9000
RUN rm -f /usr/local/etc/php-fpm.d/zz-docker.conf || true

# Create nginx log directory
RUN mkdir -p /var/log/nginx
# Ensure php-fpm runtime socket directory exists and has correct ownership
RUN mkdir -p /var/run/php && chown -R www-data:www-data /var/run/php

# Expose port 9000 (nginx) and start supervisor (manages both nginx and php-fpm)
EXPOSE 9000
CMD ["/usr/bin/supervisord", "-c", "/etc/supervisor/conf.d/supervisord.conf"]
