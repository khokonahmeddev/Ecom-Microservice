<?php

use App\Jobs\SendReportJob;
use Illuminate\Support\Facades\Route;

Route::get('/', function () {
    return view('welcome');
});


Route::get('job', function (){
    SendReportJob::dispatch();
});