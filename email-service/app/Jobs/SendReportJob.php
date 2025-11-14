<?php

namespace App\Jobs;

use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Queue\Queueable;

class SendReportJob implements ShouldQueue
{
    use Queueable;

    /**
     * Create a new job instance.
     */
    public function __construct()
    {

        \Log::info("RabbitMQ Working!");
    }

    /**
     * Execute the job.
     */
    public function handle(): void
    {
        //
    }
}
